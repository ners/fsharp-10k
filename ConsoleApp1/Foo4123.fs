namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4123 = Foo of Foo4122 | Bar

[<RequireQualifiedAccess>]
module Foo4123 =
    let foo: Foo4123 = Foo4123.Foo Foo4122.foo
