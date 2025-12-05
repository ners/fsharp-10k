namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo680 =
    | Foo of Foo679
    | Bar

[<RequireQualifiedAccess>]
module Foo680 =
    let foo: Foo680 = Foo680.Foo Foo679.foo

    let tryGetFoo (foo: Foo680) : Foo679 option =
        match foo with
        | Foo680.Foo foo -> Some foo
        | Foo680.Bar -> None
