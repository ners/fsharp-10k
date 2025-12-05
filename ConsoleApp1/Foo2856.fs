namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2856 =
    | Foo of Foo2855
    | Bar

[<RequireQualifiedAccess>]
module Foo2856 =
    let foo: Foo2856 = Foo2856.Foo Foo2855.foo

    let tryGetFoo (foo: Foo2856) : Foo2855 option =
        match foo with
        | Foo2856.Foo foo -> Some foo
        | Foo2856.Bar -> None
