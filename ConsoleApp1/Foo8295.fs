namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8295 =
    | Foo of Foo8294
    | Bar

[<RequireQualifiedAccess>]
module Foo8295 =
    let foo: Foo8295 = Foo8295.Foo Foo8294.foo

    let tryGetFoo (foo: Foo8295) : Foo8294 option =
        match foo with
        | Foo8295.Foo foo -> Some foo
        | Foo8295.Bar -> None
