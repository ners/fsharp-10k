namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8941 =
    | Foo of Foo8940
    | Bar

[<RequireQualifiedAccess>]
module Foo8941 =
    let foo: Foo8941 = Foo8941.Foo Foo8940.foo

    let tryGetFoo (foo: Foo8941) : Foo8940 option =
        match foo with
        | Foo8941.Foo foo -> Some foo
        | Foo8941.Bar -> None
