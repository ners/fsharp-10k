namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8418 =
    | Foo of Foo8417
    | Bar

[<RequireQualifiedAccess>]
module Foo8418 =
    let foo: Foo8418 = Foo8418.Foo Foo8417.foo

    let tryGetFoo (foo: Foo8418) : Foo8417 option =
        match foo with
        | Foo8418.Foo foo -> Some foo
        | Foo8418.Bar -> None
