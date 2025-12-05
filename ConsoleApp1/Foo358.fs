namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo358 =
    | Foo of Foo357
    | Bar

[<RequireQualifiedAccess>]
module Foo358 =
    let foo: Foo358 = Foo358.Foo Foo357.foo

    let tryGetFoo (foo: Foo358) : Foo357 option =
        match foo with
        | Foo358.Foo foo -> Some foo
        | Foo358.Bar -> None
