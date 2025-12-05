namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8977 =
    | Foo of Foo8976
    | Bar

[<RequireQualifiedAccess>]
module Foo8977 =
    let foo: Foo8977 = Foo8977.Foo Foo8976.foo

    let tryGetFoo (foo: Foo8977) : Foo8976 option =
        match foo with
        | Foo8977.Foo foo -> Some foo
        | Foo8977.Bar -> None
