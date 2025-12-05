namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8536 =
    | Foo of Foo8535
    | Bar

[<RequireQualifiedAccess>]
module Foo8536 =
    let foo: Foo8536 = Foo8536.Foo Foo8535.foo

    let tryGetFoo (foo: Foo8536) : Foo8535 option =
        match foo with
        | Foo8536.Foo foo -> Some foo
        | Foo8536.Bar -> None
