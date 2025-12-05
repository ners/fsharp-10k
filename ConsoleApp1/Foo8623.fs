namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8623 =
    | Foo of Foo8622
    | Bar

[<RequireQualifiedAccess>]
module Foo8623 =
    let foo: Foo8623 = Foo8623.Foo Foo8622.foo

    let tryGetFoo (foo: Foo8623) : Foo8622 option =
        match foo with
        | Foo8623.Foo foo -> Some foo
        | Foo8623.Bar -> None
