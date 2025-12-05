namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8002 =
    | Foo of Foo8001
    | Bar

[<RequireQualifiedAccess>]
module Foo8002 =
    let foo: Foo8002 = Foo8002.Foo Foo8001.foo

    let tryGetFoo (foo: Foo8002) : Foo8001 option =
        match foo with
        | Foo8002.Foo foo -> Some foo
        | Foo8002.Bar -> None
