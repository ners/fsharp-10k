namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8141 =
    | Foo of Foo8140
    | Bar

[<RequireQualifiedAccess>]
module Foo8141 =
    let foo: Foo8141 = Foo8141.Foo Foo8140.foo

    let tryGetFoo (foo: Foo8141) : Foo8140 option =
        match foo with
        | Foo8141.Foo foo -> Some foo
        | Foo8141.Bar -> None
