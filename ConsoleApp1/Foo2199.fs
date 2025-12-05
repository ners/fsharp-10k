namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2199 =
    | Foo of Foo2198
    | Bar

[<RequireQualifiedAccess>]
module Foo2199 =
    let foo: Foo2199 = Foo2199.Foo Foo2198.foo

    let tryGetFoo (foo: Foo2199) : Foo2198 option =
        match foo with
        | Foo2199.Foo foo -> Some foo
        | Foo2199.Bar -> None
