namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2428 =
    | Foo of Foo2427
    | Bar

[<RequireQualifiedAccess>]
module Foo2428 =
    let foo: Foo2428 = Foo2428.Foo Foo2427.foo

    let tryGetFoo (foo: Foo2428) : Foo2427 option =
        match foo with
        | Foo2428.Foo foo -> Some foo
        | Foo2428.Bar -> None
