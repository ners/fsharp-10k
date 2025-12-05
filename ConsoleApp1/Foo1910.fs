namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1910 =
    | Foo of Foo1909
    | Bar

[<RequireQualifiedAccess>]
module Foo1910 =
    let foo: Foo1910 = Foo1910.Foo Foo1909.foo

    let tryGetFoo (foo: Foo1910) : Foo1909 option =
        match foo with
        | Foo1910.Foo foo -> Some foo
        | Foo1910.Bar -> None
