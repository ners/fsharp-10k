namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2457 =
    | Foo of Foo2456
    | Bar

[<RequireQualifiedAccess>]
module Foo2457 =
    let foo: Foo2457 = Foo2457.Foo Foo2456.foo

    let tryGetFoo (foo: Foo2457) : Foo2456 option =
        match foo with
        | Foo2457.Foo foo -> Some foo
        | Foo2457.Bar -> None
