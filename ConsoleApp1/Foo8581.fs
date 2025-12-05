namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8581 =
    | Foo of Foo8580
    | Bar

[<RequireQualifiedAccess>]
module Foo8581 =
    let foo: Foo8581 = Foo8581.Foo Foo8580.foo

    let tryGetFoo (foo: Foo8581) : Foo8580 option =
        match foo with
        | Foo8581.Foo foo -> Some foo
        | Foo8581.Bar -> None
