namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8403 =
    | Foo of Foo8402
    | Bar

[<RequireQualifiedAccess>]
module Foo8403 =
    let foo: Foo8403 = Foo8403.Foo Foo8402.foo

    let tryGetFoo (foo: Foo8403) : Foo8402 option =
        match foo with
        | Foo8403.Foo foo -> Some foo
        | Foo8403.Bar -> None
