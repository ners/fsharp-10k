namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2857 =
    | Foo of Foo2856
    | Bar

[<RequireQualifiedAccess>]
module Foo2857 =
    let foo: Foo2857 = Foo2857.Foo Foo2856.foo

    let tryGetFoo (foo: Foo2857) : Foo2856 option =
        match foo with
        | Foo2857.Foo foo -> Some foo
        | Foo2857.Bar -> None
