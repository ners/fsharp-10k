namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4058 = Foo of Foo4057 | Bar

[<RequireQualifiedAccess>]
module Foo4058 =
    let foo: Foo4058 = Foo4058.Foo Foo4057.foo
