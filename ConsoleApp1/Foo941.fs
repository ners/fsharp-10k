namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo941 =
    | Foo of Foo940
    | Bar

[<RequireQualifiedAccess>]
module Foo941 =
    let foo: Foo941 = Foo941.Foo Foo940.foo

    let tryGetFoo (foo: Foo941) : Foo940 option =
        match foo with
        | Foo941.Foo foo -> Some foo
        | Foo941.Bar -> None
