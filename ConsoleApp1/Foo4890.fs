namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4890 =
    | Foo of Foo4889
    | Bar

[<RequireQualifiedAccess>]
module Foo4890 =
    let foo: Foo4890 = Foo4890.Foo Foo4889.foo

    let tryGetFoo (foo: Foo4890) : Foo4889 option =
        match foo with
        | Foo4890.Foo foo -> Some foo
        | Foo4890.Bar -> None
