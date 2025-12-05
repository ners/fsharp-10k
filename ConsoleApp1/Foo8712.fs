namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8712 =
    | Foo of Foo8711
    | Bar

[<RequireQualifiedAccess>]
module Foo8712 =
    let foo: Foo8712 = Foo8712.Foo Foo8711.foo

    let tryGetFoo (foo: Foo8712) : Foo8711 option =
        match foo with
        | Foo8712.Foo foo -> Some foo
        | Foo8712.Bar -> None
