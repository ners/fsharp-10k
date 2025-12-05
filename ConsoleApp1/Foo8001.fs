namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8001 =
    | Foo of Foo8000
    | Bar

[<RequireQualifiedAccess>]
module Foo8001 =
    let foo: Foo8001 = Foo8001.Foo Foo8000.foo

    let tryGetFoo (foo: Foo8001) : Foo8000 option =
        match foo with
        | Foo8001.Foo foo -> Some foo
        | Foo8001.Bar -> None
