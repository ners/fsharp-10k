namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2539 =
    | Foo of Foo2538
    | Bar

[<RequireQualifiedAccess>]
module Foo2539 =
    let foo: Foo2539 = Foo2539.Foo Foo2538.foo

    let tryGetFoo (foo: Foo2539) : Foo2538 option =
        match foo with
        | Foo2539.Foo foo -> Some foo
        | Foo2539.Bar -> None
