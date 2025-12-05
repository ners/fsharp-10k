namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8942 =
    | Foo of Foo8941
    | Bar

[<RequireQualifiedAccess>]
module Foo8942 =
    let foo: Foo8942 = Foo8942.Foo Foo8941.foo

    let tryGetFoo (foo: Foo8942) : Foo8941 option =
        match foo with
        | Foo8942.Foo foo -> Some foo
        | Foo8942.Bar -> None
