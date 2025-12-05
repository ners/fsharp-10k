namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9213 =
    | Foo of Foo9212
    | Bar

[<RequireQualifiedAccess>]
module Foo9213 =
    let foo: Foo9213 = Foo9213.Foo Foo9212.foo

    let tryGetFoo (foo: Foo9213) : Foo9212 option =
        match foo with
        | Foo9213.Foo foo -> Some foo
        | Foo9213.Bar -> None
