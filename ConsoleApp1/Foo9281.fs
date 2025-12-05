namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9281 =
    | Foo of Foo9280
    | Bar

[<RequireQualifiedAccess>]
module Foo9281 =
    let foo: Foo9281 = Foo9281.Foo Foo9280.foo

    let tryGetFoo (foo: Foo9281) : Foo9280 option =
        match foo with
        | Foo9281.Foo foo -> Some foo
        | Foo9281.Bar -> None
