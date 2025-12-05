namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1887 =
    | Foo of Foo1886
    | Bar

[<RequireQualifiedAccess>]
module Foo1887 =
    let foo: Foo1887 = Foo1887.Foo Foo1886.foo

    let tryGetFoo (foo: Foo1887) : Foo1886 option =
        match foo with
        | Foo1887.Foo foo -> Some foo
        | Foo1887.Bar -> None
