namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1835 =
    | Foo of Foo1834
    | Bar

[<RequireQualifiedAccess>]
module Foo1835 =
    let foo: Foo1835 = Foo1835.Foo Foo1834.foo

    let tryGetFoo (foo: Foo1835) : Foo1834 option =
        match foo with
        | Foo1835.Foo foo -> Some foo
        | Foo1835.Bar -> None
