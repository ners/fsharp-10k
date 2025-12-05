namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8770 =
    | Foo of Foo8769
    | Bar

[<RequireQualifiedAccess>]
module Foo8770 =
    let foo: Foo8770 = Foo8770.Foo Foo8769.foo

    let tryGetFoo (foo: Foo8770) : Foo8769 option =
        match foo with
        | Foo8770.Foo foo -> Some foo
        | Foo8770.Bar -> None
