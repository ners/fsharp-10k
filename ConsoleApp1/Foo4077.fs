namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4077 = Foo of Foo4076 | Bar

[<RequireQualifiedAccess>]
module Foo4077 =
    let foo: Foo4077 = Foo4077.Foo Foo4076.foo
