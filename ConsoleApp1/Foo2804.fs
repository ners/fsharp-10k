namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2804 =
    | Foo of Foo2803
    | Bar

[<RequireQualifiedAccess>]
module Foo2804 =
    let foo: Foo2804 = Foo2804.Foo Foo2803.foo

    let tryGetFoo (foo: Foo2804) : Foo2803 option =
        match foo with
        | Foo2804.Foo foo -> Some foo
        | Foo2804.Bar -> None
