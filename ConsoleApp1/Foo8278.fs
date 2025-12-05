namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8278 =
    | Foo of Foo8277
    | Bar

[<RequireQualifiedAccess>]
module Foo8278 =
    let foo: Foo8278 = Foo8278.Foo Foo8277.foo

    let tryGetFoo (foo: Foo8278) : Foo8277 option =
        match foo with
        | Foo8278.Foo foo -> Some foo
        | Foo8278.Bar -> None
