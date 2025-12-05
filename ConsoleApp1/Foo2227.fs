namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2227 =
    | Foo of Foo2226
    | Bar

[<RequireQualifiedAccess>]
module Foo2227 =
    let foo: Foo2227 = Foo2227.Foo Foo2226.foo

    let tryGetFoo (foo: Foo2227) : Foo2226 option =
        match foo with
        | Foo2227.Foo foo -> Some foo
        | Foo2227.Bar -> None
