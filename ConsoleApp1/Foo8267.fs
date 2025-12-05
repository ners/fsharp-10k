namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8267 =
    | Foo of Foo8266
    | Bar

[<RequireQualifiedAccess>]
module Foo8267 =
    let foo: Foo8267 = Foo8267.Foo Foo8266.foo

    let tryGetFoo (foo: Foo8267) : Foo8266 option =
        match foo with
        | Foo8267.Foo foo -> Some foo
        | Foo8267.Bar -> None
