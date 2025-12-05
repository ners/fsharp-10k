namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9212 =
    | Foo of Foo9211
    | Bar

[<RequireQualifiedAccess>]
module Foo9212 =
    let foo: Foo9212 = Foo9212.Foo Foo9211.foo

    let tryGetFoo (foo: Foo9212) : Foo9211 option =
        match foo with
        | Foo9212.Foo foo -> Some foo
        | Foo9212.Bar -> None
