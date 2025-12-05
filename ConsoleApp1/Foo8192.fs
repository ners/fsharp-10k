namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8192 =
    | Foo of Foo8191
    | Bar

[<RequireQualifiedAccess>]
module Foo8192 =
    let foo: Foo8192 = Foo8192.Foo Foo8191.foo

    let tryGetFoo (foo: Foo8192) : Foo8191 option =
        match foo with
        | Foo8192.Foo foo -> Some foo
        | Foo8192.Bar -> None
