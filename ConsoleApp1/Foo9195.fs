namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9195 =
    | Foo of Foo9194
    | Bar

[<RequireQualifiedAccess>]
module Foo9195 =
    let foo: Foo9195 = Foo9195.Foo Foo9194.foo

    let tryGetFoo (foo: Foo9195) : Foo9194 option =
        match foo with
        | Foo9195.Foo foo -> Some foo
        | Foo9195.Bar -> None
