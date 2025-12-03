namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4941 = Foo of Foo4940 | Bar

[<RequireQualifiedAccess>]
module Foo4941 =
    let foo: Foo4941 = Foo4941.Foo Foo4940.foo
