namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1840 =
    | Foo of Foo1839
    | Bar

[<RequireQualifiedAccess>]
module Foo1840 =
    let foo: Foo1840 = Foo1840.Foo Foo1839.foo

    let tryGetFoo (foo: Foo1840) : Foo1839 option =
        match foo with
        | Foo1840.Foo foo -> Some foo
        | Foo1840.Bar -> None
