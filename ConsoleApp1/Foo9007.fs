namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9007 =
    | Foo of Foo9006
    | Bar

[<RequireQualifiedAccess>]
module Foo9007 =
    let foo: Foo9007 = Foo9007.Foo Foo9006.foo

    let tryGetFoo (foo: Foo9007) : Foo9006 option =
        match foo with
        | Foo9007.Foo foo -> Some foo
        | Foo9007.Bar -> None
