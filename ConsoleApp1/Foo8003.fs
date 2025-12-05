namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8003 =
    | Foo of Foo8002
    | Bar

[<RequireQualifiedAccess>]
module Foo8003 =
    let foo: Foo8003 = Foo8003.Foo Foo8002.foo

    let tryGetFoo (foo: Foo8003) : Foo8002 option =
        match foo with
        | Foo8003.Foo foo -> Some foo
        | Foo8003.Bar -> None
