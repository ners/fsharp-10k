namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8216 =
    | Foo of Foo8215
    | Bar

[<RequireQualifiedAccess>]
module Foo8216 =
    let foo: Foo8216 = Foo8216.Foo Foo8215.foo

    let tryGetFoo (foo: Foo8216) : Foo8215 option =
        match foo with
        | Foo8216.Foo foo -> Some foo
        | Foo8216.Bar -> None
