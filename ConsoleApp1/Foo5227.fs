namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5227 =
    | Foo of Foo5226
    | Bar

[<RequireQualifiedAccess>]
module Foo5227 =
    let foo: Foo5227 = Foo5227.Foo Foo5226.foo

    let tryGetFoo (foo: Foo5227) : Foo5226 option =
        match foo with
        | Foo5227.Foo foo -> Some foo
        | Foo5227.Bar -> None
