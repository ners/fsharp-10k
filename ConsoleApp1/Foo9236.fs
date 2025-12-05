namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9236 =
    | Foo of Foo9235
    | Bar

[<RequireQualifiedAccess>]
module Foo9236 =
    let foo: Foo9236 = Foo9236.Foo Foo9235.foo

    let tryGetFoo (foo: Foo9236) : Foo9235 option =
        match foo with
        | Foo9236.Foo foo -> Some foo
        | Foo9236.Bar -> None
