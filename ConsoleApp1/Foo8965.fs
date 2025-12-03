namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8965 = Foo of Foo8964 | Bar

[<RequireQualifiedAccess>]
module Foo8965 =
    let foo: Foo8965 = Foo8965.Foo Foo8964.foo
