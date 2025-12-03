namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8443 = Foo of Foo8442 | Bar

[<RequireQualifiedAccess>]
module Foo8443 =
    let foo: Foo8443 = Foo8443.Foo Foo8442.foo
