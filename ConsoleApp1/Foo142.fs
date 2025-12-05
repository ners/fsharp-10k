namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo142 =
    | Foo of Foo141
    | Bar

[<RequireQualifiedAccess>]
module Foo142 =
    let foo: Foo142 = Foo142.Foo Foo141.foo

    let tryGetFoo (foo: Foo142) : Foo141 option =
        match foo with
        | Foo142.Foo foo -> Some foo
        | Foo142.Bar -> None
