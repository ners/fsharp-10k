namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8142 =
    | Foo of Foo8141
    | Bar

[<RequireQualifiedAccess>]
module Foo8142 =
    let foo: Foo8142 = Foo8142.Foo Foo8141.foo

    let tryGetFoo (foo: Foo8142) : Foo8141 option =
        match foo with
        | Foo8142.Foo foo -> Some foo
        | Foo8142.Bar -> None
