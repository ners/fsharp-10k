namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8929 =
    | Foo of Foo8928
    | Bar

[<RequireQualifiedAccess>]
module Foo8929 =
    let foo: Foo8929 = Foo8929.Foo Foo8928.foo

    let tryGetFoo (foo: Foo8929) : Foo8928 option =
        match foo with
        | Foo8929.Foo foo -> Some foo
        | Foo8929.Bar -> None
