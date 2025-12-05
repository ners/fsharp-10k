namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8212 =
    | Foo of Foo8211
    | Bar

[<RequireQualifiedAccess>]
module Foo8212 =
    let foo: Foo8212 = Foo8212.Foo Foo8211.foo

    let tryGetFoo (foo: Foo8212) : Foo8211 option =
        match foo with
        | Foo8212.Foo foo -> Some foo
        | Foo8212.Bar -> None
