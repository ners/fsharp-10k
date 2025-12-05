namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5804 =
    | Foo of Foo5803
    | Bar

[<RequireQualifiedAccess>]
module Foo5804 =
    let foo: Foo5804 = Foo5804.Foo Foo5803.foo

    let tryGetFoo (foo: Foo5804) : Foo5803 option =
        match foo with
        | Foo5804.Foo foo -> Some foo
        | Foo5804.Bar -> None
