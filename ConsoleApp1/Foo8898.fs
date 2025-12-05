namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8898 =
    | Foo of Foo8897
    | Bar

[<RequireQualifiedAccess>]
module Foo8898 =
    let foo: Foo8898 = Foo8898.Foo Foo8897.foo

    let tryGetFoo (foo: Foo8898) : Foo8897 option =
        match foo with
        | Foo8898.Foo foo -> Some foo
        | Foo8898.Bar -> None
