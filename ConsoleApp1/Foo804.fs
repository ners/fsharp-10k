namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo804 =
    | Foo of Foo803
    | Bar

[<RequireQualifiedAccess>]
module Foo804 =
    let foo: Foo804 = Foo804.Foo Foo803.foo

    let tryGetFoo (foo: Foo804) : Foo803 option =
        match foo with
        | Foo804.Foo foo -> Some foo
        | Foo804.Bar -> None
