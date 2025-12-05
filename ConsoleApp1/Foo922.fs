namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo922 =
    | Foo of Foo921
    | Bar

[<RequireQualifiedAccess>]
module Foo922 =
    let foo: Foo922 = Foo922.Foo Foo921.foo

    let tryGetFoo (foo: Foo922) : Foo921 option =
        match foo with
        | Foo922.Foo foo -> Some foo
        | Foo922.Bar -> None
