namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4168 = Foo of Foo4167 | Bar

[<RequireQualifiedAccess>]
module Foo4168 =
    let foo: Foo4168 = Foo4168.Foo Foo4167.foo
