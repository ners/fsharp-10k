namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4226 = Foo of Foo4225 | Bar

[<RequireQualifiedAccess>]
module Foo4226 =
    let foo: Foo4226 = Foo4226.Foo Foo4225.foo
