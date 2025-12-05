namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9168 =
    | Foo of Foo9167
    | Bar

[<RequireQualifiedAccess>]
module Foo9168 =
    let foo: Foo9168 = Foo9168.Foo Foo9167.foo

    let tryGetFoo (foo: Foo9168) : Foo9167 option =
        match foo with
        | Foo9168.Foo foo -> Some foo
        | Foo9168.Bar -> None
