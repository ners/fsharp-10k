namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9196 =
    | Foo of Foo9195
    | Bar

[<RequireQualifiedAccess>]
module Foo9196 =
    let foo: Foo9196 = Foo9196.Foo Foo9195.foo

    let tryGetFoo (foo: Foo9196) : Foo9195 option =
        match foo with
        | Foo9196.Foo foo -> Some foo
        | Foo9196.Bar -> None
