namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4804 =
    | Foo of Foo4803
    | Bar

[<RequireQualifiedAccess>]
module Foo4804 =
    let foo: Foo4804 = Foo4804.Foo Foo4803.foo

    let tryGetFoo (foo: Foo4804) : Foo4803 option =
        match foo with
        | Foo4804.Foo foo -> Some foo
        | Foo4804.Bar -> None
