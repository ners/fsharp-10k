namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo865 =
    | Foo of Foo864
    | Bar

[<RequireQualifiedAccess>]
module Foo865 =
    let foo: Foo865 = Foo865.Foo Foo864.foo

    let tryGetFoo (foo: Foo865) : Foo864 option =
        match foo with
        | Foo865.Foo foo -> Some foo
        | Foo865.Bar -> None
