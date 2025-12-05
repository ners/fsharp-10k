namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo418 =
    | Foo of Foo417
    | Bar

[<RequireQualifiedAccess>]
module Foo418 =
    let foo: Foo418 = Foo418.Foo Foo417.foo

    let tryGetFoo (foo: Foo418) : Foo417 option =
        match foo with
        | Foo418.Foo foo -> Some foo
        | Foo418.Bar -> None
